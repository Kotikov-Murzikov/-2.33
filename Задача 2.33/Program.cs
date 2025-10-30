
Console.Write("Сколько лет Тане?: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Сколько лет Мите?: ");
double y = Convert.ToDouble(Console.ReadLine());

double g;
g = (x + y)/2;
double r = Math.Round(g, 2);
double w;
w = Math.Abs(x - (x + y)/2);
double v = Math.Round(w, 2);
double p;
p = Math.Abs(y - (x + y)/2);
double l = Math.Round(p, 2);

Console.WriteLine($"Средний возраст Тани и Мити равен: {r} лет. Разница между возрастом Тани со средним возрастом: {v} лет. Разница между возрастом Мити со средним возрастом равна: {l} лет.");