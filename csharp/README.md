# [Unit testing C# with NUnit and .NET Core](https://learn.microsoft.com/en-gb/dotnet/core/testing/unit-testing-csharp-with-nunit#adding-more-features)
1. in root directory
   ```
   dotnet new sln
   ```
2. create class library
   ```
   mkdir myjinxin && pushd myjinxin
   dotnet new classlib
   ```
3. rename Class1.cs
   ```
   mv Class1.cs Kata.cs
   ```
4. add project to sln
   ```
   popd
   dotnet sln add myjinxin/myjinxin.csproj
   ```
5. create myjinxin.Tests directory
   ```
   mkdir myjinxin.Tests && pushd myjinxin.Tests
   ```
6. new NUnit project
   ```
   dotnet new nunit && dotnet add reference ../myjinxin/myjinxin.csproj
   ```
7. add nunit project to sln
   ```
   popd
   dotnet sln add myjinxin.Tests/myjinxin.Tests.csproj
   ```
8. gitignore
   ```
   dotnet new gitignore
   ```
9.  run test
   ```
   dotnet test
   ```