using System;
using System.Collections.Generic;

class Person
{
    protected string name;
    protected int age;
    protected string nationality;

    public Person(string name, int age, string nationality)
    {
        this.name = name;
        this.age = age;
        this.nationality = nationality;
    }

    public virtual void display()
    {
        Console.Write($"Ten: {name} | Tuoi: {age} | Quoc tich: {nationality}");
    }
}

class Player : Person
{
    private int number;
    private string position;
    private Team team;

    public Team Team { get { return team; } set { team = value; } }

    public Player(string name, int age, string nationality, int number, string position)
        : base(name, age, nationality)
    {
        this.number = number;
        this.position = position;
    }

    public override void display()
    {
        base.display();
        Console.WriteLine($" | So ao: {number} | Vi tri: {position}");
    }
}

class Coach : Person
{
    private int year;

    public Coach(string name, int age, string nationality, int year)
        : base(name, age, nationality)
    {
        this.year = year;
    }

    public override void display()
    {
        base.display();
        Console.WriteLine($" | Kinh nghiem: {year} nam");
    }
}

class Team
{
    private string name;
    private List<Player> listOfPlayer;
    private Coach coach;

    public Team(string name, Coach coach)
    {
        this.name = name;
        this.coach = coach;
        this.listOfPlayer = new List<Player>();
    }

    public void AddPlayer(Player p)
    {
        p.Team = this;
        listOfPlayer.Add(p);
    }

    public void display()
    {
        Console.WriteLine($"=== DOI BONG: {name} ===");
        Console.Write("Huan luyen vien -> ");
        coach.display();

        Console.WriteLine("Danh sach cau thu:");
        foreach (Player p in listOfPlayer)
        {
            Console.Write("  - ");
            p.display();
        }
    }
}

class Program
{
    static void Main()
    {
        Coach hlv = new Coach("Kim Sang-sik", 47, "Han Quoc", 10);
        Team dtVietNam = new Team("Doi tuyen Viet Nam", hlv);

        Player p1 = new Player("Nguyen Quang Hai", 27, "Viet Nam", 19, "Tien ve");
        Player p2 = new Player("Nguyen Tien Linh", 26, "Viet Nam", 22, "Tien dao");

        dtVietNam.AddPlayer(p1);
        dtVietNam.AddPlayer(p2);

        dtVietNam.display();
    }
}

