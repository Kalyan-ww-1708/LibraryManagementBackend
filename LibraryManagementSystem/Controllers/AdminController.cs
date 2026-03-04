
using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Context;
using LibraryManagementSystem.Models.Dto;
using LibraryManagementSystem.Models.Entitites;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    public AdminController(ApplicationDbContext _dbContext)
    {
        this._dbContext = _dbContext;
    }

    [HttpGet]
    public IActionResult GetAdmins()
    {
        var Admin = _dbContext.Admins.ToList();

        return Ok(Admin);
    }
    [HttpPost]
    public IActionResult CreateAdmin(CreateAdminDto Admin) 
    {
        var AdminEntity = new AdminModel()
        {
            Id = Guid.NewGuid(),
            Name = Admin.Name,
            Email = Admin.Email,
            MobileNumber = Admin.MobileNumber,
            Password = Admin.Password,
            Role = Admin.Role
        };
        
        _dbContext.Admins.Add(AdminEntity);
        _dbContext.SaveChanges();

        return Ok(AdminEntity);

    }

}
   
