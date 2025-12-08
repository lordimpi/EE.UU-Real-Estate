using Microsoft.AspNetCore.Identity;
using Moq;
using RealState.Common.Entities;

namespace RealState.Tests.TestHelpers;

public static class FakeUserManager
{
    public static Mock<UserManager<OwnerEntity>> Create()
    {
        var store = new Mock<IUserStore<OwnerEntity>>();
        return new Mock<UserManager<OwnerEntity>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }
}