# Test Attributes

## Overview

Using a package with test attribute support is highly advised, as they enable the `Arrange` part of `Arrange-Act-Assert` setup via the test method's signature itself. The essential attribute is [[RandomData]](<xref:Werecodent.CreateAndFake.xUnit.v3.RandomDataAttribute>), when attached to a test method, triggers all parameters for that method to be randomized or controlled via additional parameter attributes:

> ### Attachable Attributes
>
> * [[Cap]](<xref:Werecodent.CreateAndFake.xUnit.v3.CapAttribute>) - Create the value within a range.
> * [[Size]](<xref:Werecodent.CreateAndFake.xUnit.v3.SizeAttribute>) - Create the collection with between min and max items.
> * [[Stub]](<xref:Werecodent.CreateAndFake.xUnit.v3.StubAttribute>) - Create the object as a stub.
> * [[Fake]](<xref:Werecodent.CreateAndFake.xUnit.v3.FakeAttribute>) - Create the object as a stub with random behavior.
> * [[Copy]](<xref:Werecodent.CreateAndFake.xUnit.v3.CopyAttribute>) - Create the object as a deep clone of a previous parameter.
> * [[Unique]](<xref:Werecodent.CreateAndFake.xUnit.v3.UniqueAttribute>) - Create the attached object sharing no identifiable data with previous parameters.
> * [[Inject]](<xref:Werecodent.CreateAndFake.xUnit.v3.InjectAttribute>) - Create the parameter using value injection with all previous parameters.

Only one attribute may be applied to each parameter. Without a parameter attribute, randomized values are created as variants so they don't equal by value.

## RandomDataAttribute

> ```csharp
> [Theory, RandomData]
> public static void CollidesWith_FalseWithDifferentPositions(
>     Sprite a, Sprite b)
> {
>     a.CollidesWith(b).Assert().Is(false);
> }
> ```

### CapAttribute

> ```csharp
> [Theory, RandomData]
> public static void Cap_LimitsRange(
>     [Cap(5)] int low, [Cap(5,9)] int high)
> {
>     low.Assert().IsLessThan(high);
> }
> ```

### SizeAttribute

> ```csharp
> [Theory, RandomData]
> public void DrawCardFor_ThrowsWithMaxHandSize(
>     PokerGame deck, [Size(5)] List<Cards> hand)
> {
>     deck.Assert(x => x.DrawCardFor(hand)).Throws<Exception>();
> }
> ```

### StubAttribute

> ```csharp
> [Theory, RandomData]
> public static void CanSpeakTo_FalseWhenSilenced(
>     Player hero, [Stub] Character monster)
> {
>     monster.IsSilenced.SetupReturn(true);
>
>     hero.CanSpeakTo(monster).Assert().Is(false);
> }
> ```

### FakeAttribute

> ```csharp
> [Theory, RandomData]
> public static void AddToCollection_WorksForAnyTitle(
>     Library storage, [Fake] Book text)
> {
>     string? section = storage.AddToCollection(text);
>     section.Assert().IsNot(null);
> }
> ```

### CopyAttribute

> ```csharp
> [Theory, RandomData]
> public static void CollidesWith_TrueWithSamePosition(
>     Sprite a, [Copy] Sprite b)
> {
>     a.CollidesWith(b).Assert().Is(true);
> }
> ```

### UniqueAttribute

> ```csharp
> [Theory, RandomData]
> public void GetAccountDetails_MultiTenantSecure(
>     Customer a, [Unique] Customer b)
> {
>     _testDb.Add([a, b]);
>     _testInstance.GetAccountDetails(a.Id).Assert().UniqueFrom(b);
> }
> ```

### InjectAttribute

> ```csharp
> [Theory, RandomData]
> public static void GetMovieDetails_ReturnsFound(
>     [Stub] IStorage db, [Injected] Endpoint api, Details movie)
> {
>     db.Find(movie.Name).SetupReturn(movie);
> 
>     api.GetMovieDetails(movie.Name).Assert().Is(movie);
> }
> ```
