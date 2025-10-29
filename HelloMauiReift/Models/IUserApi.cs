using System.CodeDom.Compiler;
using Refit;

namespace HelloMauiReift.Models;

public interface IUserApi
{
    [Get("/users")]
    Task<List<User>> GetUsers();
}
