using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Warehouse.Api.Data;

/// <summary>CSDL lưu giờ UTC; khi đọc lên gắn Kind = Utc để JSON có hậu tố Z.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
