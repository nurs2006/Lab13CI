# Lab13CI — регрессиялық тестілеу және CI (GitHub Actions)

## Құрылымы
- `Lab13App/` — тексерілетін модульдер: `Statistics.Average/Max` (№7 лаб), `Classifier.Classify` (№9 лаб)
- `Lab13App.Tests/` — NUnit тесттері: `[Category("Smoke")]` (5 тест) және `[Category("Regression")]` (18 тест)
- `.github/workflows/tests.yml` — CI конвейері: Smoke job → Full regression + coverage job
- `step5/AverageRegressionTests.cs` — 5-қадамда жобаға қосылатын тест

## Жергілікті іске қосу
```bash
dotnet test --filter "TestCategory=Smoke"
dotnet test --filter "TestCategory=Regression"
dotnet test --collect:"XPlat Code Coverage"
```

## Орындау реті
1. GitHub-та бос `Lab13CI` репозиторийін ашу (README-сіз), содан кейін:
   ```bash
   git init && git add . && git commit -m "Lab13: project, tests and CI"
   git branch -M main
   git remote add origin https://github.com/<логин>/Lab13CI.git
   git push -u origin main
   ```
   Actions бетінде екі job те жасыл болуы керек (скриншот: сәтті іске қосу).
2. Регрессия: `Lab13App/Statistics.cs` ішінде
   `return (double)sum / numbers.Length;` → `return sum / numbers.Length;`
   ```bash
   git commit -am "Refactor Average (introduces regression)" && git push
   ```
   Smoke job құлайды, Regression job өткізіліп кетеді (скриншот + журнал).
3. Түзету: `(double)` қайтару, `step5/AverageRegressionTests.cs` файлын `Lab13App.Tests/` ішіне көшіру:
   ```bash
   mv step5/AverageRegressionTests.cs Lab13App.Tests/
   git add . && git commit -m "Fix Average integer division, add regression test" && git push
   ```
   Конвейер қайта жасыл болады; Summary бетінде `coverage-report` артефактісі пайда болады.
