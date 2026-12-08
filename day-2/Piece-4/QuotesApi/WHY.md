# Why a rich domain model for Quote?

**Before (anemic):** `Quote` was just public getters and setters. Any one could write `new Quote { Text = "", Author = null }` and save it. The only checks lived in the POST endpoint (`CreateQuoteRequest` attributes), so any other code path skipped them. Anyone could also do `quote.Text = "something else"`, and `DELETE` physically removed the row.

**After (rich):**
- **Invariants:** `Quote.Create(author, text)` is the only way to build a quote. The constructor is private. It trims, then rejects empty or whitespace text (max 1000) and empty or whitespace author (max 200). An invalid `Quote` object cannot exist.
- **Immutable Text:** `Text` has a private setter and there is no update method. The compiler now blocks any code that tries to edit a quote's text. A quote means the same thing for its whole life.
- **Soft delete:** `IsDeleted` is private-set and only `quote.Delete()` changes it. The repository calls that instead of `Remove`, and a query filter in `QuotesDbContext` hides deleted quotes from every read, so no endpoint has to remember to check.

**Bug it catches:** Say a teammate adds a bulk-import endpoint next month and writes `new Quote { Text = hugeString }`. In the anemic version it skips the DTO checks and a 5000-character quote goes into the database. In the rich version it won't compile, and `Create` returns a 400 error.

Also, a quote that was deleted by mistake is not lost. The row stays in the database with `IsDeleted = 1`, so it can be restored.
