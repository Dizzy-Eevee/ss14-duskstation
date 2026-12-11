using Content.Shared.DeviceLinking.Systems;
using Content.Shared.Interaction;
using Content.Shared.Interaction.Events;
using Content.Shared.Popups;
using Content.Shared.Station;
using Content.Shared.Tag;
using Content.Shared.Timing;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;
using Robust.Shared.Timing;

namespace Content.Shared._Dusk.Library;

public sealed partial class LibraryDatabaseScannerSystem : EntitySystem
{
    [Dependency] private INetManager _net = default!;
    [Dependency] private UseDelaySystem _delay = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedStationSystem _station = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private TagSystem _tag = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    private ProtoId<TagPrototype> _bookTag = "Book";
    private string[] _allowedCharacters = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C", "D", "E", "F"]; // if it's good enough for ForensicsSystem.GenerateDNA() it's good enough for me :>
    public override void Initialize()
    {
        SubscribeLocalEvent<LibraryDatabaseScannerComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<LibraryDatabaseScannerComponent, AfterInteractEvent>(OnAfterIteract);
        SubscribeLocalEvent<LibraryDatabaseScannerComponent, InteractUsingEvent>(OnInteractUsing);
    }

    private void OnMapInit(Entity<LibraryDatabaseScannerComponent> ent, ref MapInitEvent args)
    {
        var station = _station.GetOwningStation(ent.Owner);
        if (station == null || !TryComp<LibraryDatabaseComponent>(station, out var database))
            return;
        ent.Comp.LinkedDatabase = database;
    }

    private void OnAfterIteract(Entity<LibraryDatabaseScannerComponent> ent, ref AfterInteractEvent args)
    {
        if (args.Target == null || args.Handled)
            return;

        RegisterBook(ent, args.Target.Value, args.User, args.User);
        args.Handled = true;
    }

    private void OnInteractUsing(Entity<LibraryDatabaseScannerComponent> ent, ref InteractUsingEvent args)
    {
        if (args.Handled)
            return;

        RegisterBook(ent, args.Used, ent, args.User);
        args.Handled = true;
    }

    private void RegisterBook(Entity<LibraryDatabaseScannerComponent> ent, EntityUid book, EntityUid popupTarget, EntityUid user)
    {
        if (ent.Comp.LinkedDatabase == null)
        {
            var station = _station.GetOwningStation(ent.Owner);
            if (station == null || !TryComp<LibraryDatabaseComponent>(station, out var database))
                return;
            ent.Comp.LinkedDatabase = database;
        }

        if (!_tag.HasTag(book, _bookTag))
        {
            Log.Info("no book tag!");
            return;
        }

        TryComp<UseDelayComponent>(ent.Owner, out var delay);
        if (delay != null && !_delay.TryResetDelay((ent.Owner, delay), true))
            return;

        if (HasComp<BookDataComponent>(book)) // If it has BookData, it should already be in the database
        {
            Log.Info("book has data already!");
            _popup.PopupPredicted("This book is already registered!", null, popupTarget, user);
            _audio.PlayPredicted(ent.Comp.DenySound, ent.Owner, user);
            return;
        }

        Log.Info("proceeding with registration!");
        var netEntity = GetNetEntity(book);

        TryComp(book, out MetaDataComponent? metadata);

        if (_net.IsServer)
        {
            EnsureComp<BookDataComponent>(book, out var data);

            var id = GetId();
            Log.Info(string.Format("book id is {0}!", id));

            data.Id = id;

            var entry = new LibraryDatabaseEntry
            {
                Book = netEntity,
                ID = id,
                Name = metadata != null ? metadata.EntityName : "Invalid"
            };

            ent.Comp.LinkedDatabase.Entries.Add(entry);
        }

        _popup.PopupPredicted(string.Format("Book \"{0}\" added to database!", metadata != null ? metadata.EntityName : "Invalid"), null, popupTarget, user);
        _audio.PlayPredicted(ent.Comp.SuccessSound, ent.Owner, user);
    }

    private string GetId()
    {
        var result = string.Empty;
        for (var i = 0; i < 8; i++)
            result += _allowedCharacters[_random.Next(_allowedCharacters.Length)];
        return result;
    }
}
