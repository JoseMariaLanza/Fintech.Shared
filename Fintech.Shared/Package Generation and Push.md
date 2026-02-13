
dotnet build -c Release
dotnet pack -c Release
dotnet nuget push ".\Fintech.Shared\bin\Release\Fintech.Shared.1.0.3.nupkg" --source "github" --api-key "GITHUB_PAT"
