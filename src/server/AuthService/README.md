```
dotnet ef migrations add initial -s .\Auth.API\ -p .\Auth.Persistence\
```

```
dotnet ef database update -s .\Auth.API\ -p .\Auth.Persistence\
```