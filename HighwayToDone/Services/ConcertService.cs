using HighwayToDone.Models;
using HighwayToDone.Persistence;

namespace HighwayToDone.Services;

public class ConcertService
{
private readonly CsvStorage _storage;
private readonly List<Concert> _concerts;

public ConcertService(CsvStorage storage, out List<string> warnings)
{
    _storage = storage;
    _concerts = _storage.LoadConcerts(out warnings);
}

public List<Concert> GetAllConcerts()
{
    return new List<Concert>(_concerts);
}

public Concert? GetById(int id)
{
    foreach (Concert concert in _concerts)
    {
        if (concert.Id == id)
        {
            return concert;
        }
    }

    return null;
}

public List<Concert> Search(string keyword)
{
    if (string.IsNullOrWhiteSpace(keyword))
    {
        return GetAllConcerts();
    }

    string lowerKeyword = keyword.Trim().ToLower();
    List<Concert> result = new List<Concert>();

    foreach (Concert concert in _concerts)
    {
        if (concert.Band.ToLower().Contains(lowerKeyword) ||
             concert.Venue.ToLower().Contains(lowerKeyword) ||
             concert.City.ToLower().Contains(lowerKeyword))
        {
            result.Add(concert);
        }
    }

    return result;
}

public List<Concert> GetByDate(DateOnly date)
{
    List<Concert> result = new List<Concert>();

    foreach (Concert concert in _concerts)
    {
        if (concert.Date == date)
        {
            result.Add(concert);
        }
    }

    return result;
}

public List<Concert> GetConflictingConcerts(DateOnly date)
    {
    List<Concert> sameDay = GetByDate(date);

    if (sameDay.Count > 1)
    {
        return sameDay;
    }

    return new List<Concert>();
        }

public bool HasDateConflict(DateOnly date)
{
    return GetByDate(date).Count > 1;
}

public Concert AddConcert(DateOnly date, TimeOnly time, string band, string venue, string city, string price)
{
    int nextId = 1;
    foreach (Concert c in _concerts)
    {
        if (c.Id >= nextId)
        {
            nextId = c.Id + 1;
        }
    }

    Concert concert = new Concert(
        nextId,
        date,
        time,
        band.Trim(),
        venue.Trim(),
        city.Trim(),
        price.Trim());

    _concerts.Add(concert);
    return concert;
    }
}
