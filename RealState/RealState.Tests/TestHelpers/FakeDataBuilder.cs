using RealState.Common.Entities;
using RealState.Common.Enums;

namespace RealState.Tests.TestHelpers;

public static class FakeDataBuilder
{
    public static PropertyEntity BuildProperty(int id = 1)
    {
        return new PropertyEntity
        {
            IdProperty = id,
            Name = "Casa Test",
            Address = "Calle Falsa 123",
            Price = 150000,
            CodeInternal = "TST-001",
            Year = 2024,
            CreatedBy = "tester@test.com",
            Status = Status.Active
        };
    }

    public static PropertyImageEntity BuildImage(int id = 1, int propertyId = 1)
    {
        return new PropertyImageEntity
        {
            IdPropertyImage = id,
            IdProperty = propertyId,
            File = "owners/photo.png",
            Order = 1,
            Status = Status.Active
        };
    }

    public static PropertyTraceEntity BuildTrace(int id = 1, int propertyId = 1)
    {
        return new PropertyTraceEntity
        {
            IdPropertyTrace = id,
            IdProperty = propertyId,
            Name = "Venta Test",
            Value = 200000,
            Tax = 5000,
            Notes = "Nota de prueba",
            Status = Status.Active
        };
    }
}