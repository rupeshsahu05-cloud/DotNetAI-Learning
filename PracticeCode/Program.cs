Console.WriteLine("Hello, World!");

TestLinq();

void TestLinq()
{
    var list = new List<int> { 1, 2, 3 };
    var q = list.Where(x => x > 1);
    list.Add(4);
    Console.WriteLine(q.Count());
}