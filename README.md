# GenericDatabase

A small in-memory database for Unity, written in plain C#, with an editor window for browsing the data. I wrote it in 2022 to practise generic code and abstractions.

## What it does

- Entity types (`DBMetaEntity`) hold entities (`DBEntity`) in an array-backed store, with lookup by id, name or index
- Find, filter and sort entities with predicates
- Save and load the whole database to a binary file under `Assets/Resources`
- An editor window to browse entity types and their data: **Window > DBEditor**

## Example

```csharp
var missions = new DBMetaEntity("Missions");
DBRepo.Instance.AddMeta(missions);

var first = new DB_MissionDef(missions) { Name = "First contact" };

var active = missions.FindEntities(
    e => ((DB_MissionDef)e).CurrentStatus == DB_MissionDef.Status.Active);

DbUtils.SaveDatabase();
```

The `Examples` folder has a few entity types (missions, objectives, rewards) that show how to define your own.

## Status

An experiment, not maintained. Saving uses `BinaryFormatter`, which newer .NET versions mark as unsafe for data you don't trust.

## License

GNU General Public License v3.0. See [LICENSE](LICENSE).
