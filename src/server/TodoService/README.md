```
dotnet ef migrations add initial -s .\Todo.API\ -p .\Todo.Persistence\
```

```
dotnet ef database update -s .\Todo.API\ -p .\Todo.Persistence\
```