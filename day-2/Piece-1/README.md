# Quotes API: Testable Clock

## What we did

- Added an `IClock` service that provides the current UTC time.
- Registered the real clock as a **singleton**, so the app shares one clock service.
- Added a quote factory that uses the clock when it creates a quote.
- Registered the factory as **transient**, so a new one is made when it is needed.
- Kept the database context and quote repository **scoped**, so each web request gets its own database work.
- Added a test that gives the factory a fake clock with a fixed time.

## Why

Without a clock service, quote creation reads the real system time directly. That makes tests harder to predict. With `IClock`, the test can choose an exact time and check that the quote gets that time.

## Run the test

From the `Piece-1` folder, run:

```powershell
dotnet test .\QuotesApi.Tests\QuotesApi.Tests.csproj
```

## Flow
made a IClock Interface 
-> implemented by SystemClock_ class 
-> made IQuotefactory interface which has create method for Quote
-> QuoteFactory implement the interface which returns Quote with author,text and time
-> for testing made a fake clock which implement IClock interface
-> lastly in QuoteFactory.cs of .Tests, we get the current fixed time and the quote creation time and we check if they are equal or not, if yes, test case pass else fail
