# Engineering review: hardening pass

**Verification status:** not built as a whole (no NuGet access in the environment used). The ranking tests were run in isolation and the feed query type-checked against stubs. Treat CI as the first real build.

## Fixed: security
| Severity | Problem |
|---|---|
| Critical | `DELETE /users/{id}/delete` needed no sign-in |
| Critical | Profile and image updates trusted the user id in the body |
| Critical | Restoring a deleted account issued tokens without a password |
| Critical | Any signed-in user could accept or unaccept any answer |
| High | A confirmed password-reset code never expired (now 10 minutes) |
| High | Service permission check was inverted |
| High | Saved questions could be created or removed for other users |
| High | Any user could create or verify official entities |
| Medium | Rate limiter configured but never enabled |
| Medium | Unexpected exception messages were returned to clients |

## Fixed: behaviour
- **Feed:** ordered by a cumulative score that never aged, with no tie-breaker. Now `log10(engagement) + age`, computed in SQL. `?sort=Hot|New|Top|Unanswered`.
- Page size is capped at 100; unknown vote types are rejected.
- Validators added for question and answer updates, services, official entities and invitations.
- Added: `GET /categories/{id}`, `GET /tags/search?query=`, `PUT /notifications/mark-all-as-read`.

## Breaking changes
- `POST /users/restore` now requires `password`.
- Creating and verifying official entities requires the admin role. The code never assigns it, so seed it:
  ```sql
  INSERT INTO AspNetRoles (Id, Name, NormalizedName) VALUES (NEWID(), 'ADMIN', 'ADMIN');
  INSERT INTO AspNetUserRoles (UserId, RoleId)
  SELECT u.Id, r.Id FROM AspNetUsers u, AspNetRoles r
  WHERE u.Email = '<admin email>' AND r.NormalizedName = 'ADMIN';
  ```
- Member invitations no longer require an unused role; the handler's membership check applies.

## Open backlog (suggested order)
1. Password reset should return a single-use token instead of relying on a server flag plus email.
2. Refresh tokens: confirm they are hashed at rest and rotated on use.
3. `GET /users/{id}` and search are anonymous: check which personal fields they expose.
4. Behind a reverse proxy, configure forwarded headers or rate limits apply to the proxy's address.
5. Restrict CORS origins and Swagger in production.
6. Feed: persist the rank in an indexed column once the table is large.
7. The `Score` column no longer drives the feed; related and search still use it.
8. Declared but unimplemented routes: tags by id/slug and CRUD, entity member management, entity stats, `my-devices`, rating restore.
9. Integration tests against a real SQL Server for the feed and authorization rules.

## Rewards
- Badges and levels are defined once, in `Dalleni.Domin/Rewards/RewardCatalog.cs`.
- Awarded after domain events (counter changes) and stored in `UserRewards`; the user gets a notification.
- `GET /api/rewards/me` also backfills quietly for existing users; `GET /api/rewards/user/{id}` is read-only.
- **Requires a migration before deploying:**
  `dotnet ef migrations add AddUserRewards --project Dalleni.Infrasstructure --startup-project Dalleni.API`
  then `dotnet ef database update --project Dalleni.Infrasstructure --startup-project Dalleni.API`.
- Awards rely on the event dispatch path; anything it misses is picked up on the next `/rewards/me`.
