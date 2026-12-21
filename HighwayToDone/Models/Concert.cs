namespace HighwayToDone.Models;

public class Concert
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public string Band { get; set; } 
    public string Venue { get; set; }
    public string City { get; set; }
    public string Price { get; set; }

    public Concert(int id, DateOnly date, TimeOnly time, string band, string venue, string city, string price)
    {
        Id = id;
        Date = date;
        Time = time;
        Band = band;
        Venue = venue;
        City = city;
        Price = price;
        
    }

    public override string ToString()
    {
        return $"[{Id}] {Date:yyyy-MM-dd} {Time:HH:mm} - {Band} @ {Venue}, {City} ({Price} kr)";
    }
}