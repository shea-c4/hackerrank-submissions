

//Write MyBook class
class MyBook : Book 
{
    protected int price;
    
    public MyBook(string t, string a, int p) : base(t, a)
    {
        price = p;
    }
    
    public override void display() {
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author: {author}");
        Console.WriteLine($"Price: {price}");
    }
}
