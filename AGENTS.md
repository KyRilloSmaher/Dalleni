# Agent guide

ASP.NET Core (.NET 10), EF Core + SQL Server, MediatR, FluentValidation. Read this and `docs/ENGINEERING_REVIEW.md` first.

| Layer | Folder |
|---|---|
| HTTP, auth attributes | `Dalleni.API` |
| Use cases (`Features/<area>/Commands|Queries`), DTOs, validators | `Dalleni.Application` |
| Entities, routes (`Helpers/APIROUTES.cs`), rules | `Dalleni.Domin` |
| EF, repositories, external services | `Dalleni.Infrasstructure` |

```bash
dotnet test Dalleni.UnitTests/Dalleni.UnitTests.csproj
```

Rules:
- Take the acting user id from the token (`GetCurrentUserId()`), never from the request.
- Check ownership or membership in the handler.
- Every request DTO gets a validator.
- Catch `AppException` for expected failures; never return other exception messages.
- Feed ordering lives in `FeedRanking` and `QuestionRepository.GetFeedQuery`; keep them in step.
- `api_documentation.md` is outdated; `APIROUTES.cs` and the controllers are the contract.
