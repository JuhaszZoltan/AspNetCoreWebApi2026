using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace RoomBookingApi.Data;

// A MySQL-szolgáltató DateTime-ot és TimeSpant olvas,
// DateOnly-t és TimeOnly-t nem.
public class DateOnlyConverter() : ValueConverter<DateOnly, DateTime>(
    date => date.ToDateTime(TimeOnly.MinValue),
    value => DateOnly.FromDateTime(value));

public class TimeOnlyConverter() : ValueConverter<TimeOnly, TimeSpan>(
    time => time.ToTimeSpan(),
    value => TimeOnly.FromTimeSpan(value));
