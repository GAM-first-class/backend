using Microsoft.AspNetCore.Mvc;
using ModShop.IServices;

namespace ModShop.Controllers;

[ApiController]
public class UserController(IUserService userServices) : ControllerBase
{
    [HttpPost("users/Create")]
    public IActionResult Create(string userName, string firstName, string lastName, string email, string phoneNumber, string password)
    {
        var userId = userServices.Create(userName, firstName, lastName, email, phoneNumber, password);
        return Ok(userId);
    }

    [HttpPost("users/complete-registration")]
    public IActionResult CompleteRegistration(Guid id, string firstName, string lastName, string email)
    {
        userServices.CompleteRegistration(id, firstName, lastName, email);
        return Ok();
    }

    [HttpPut("users/Update")]
    public IActionResult Update(Guid id, string userName, string firstName, string lastName, string email, string phoneNumber, string password)
    {
        userServices.Update(id, userName, firstName, lastName, email, phoneNumber, password);
        return Ok();
    }

    [HttpGet("users/Get")]
    public IActionResult Get(Guid id)
    {
        var user = userServices.Get(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpGet("users/GetAll")]
    public IActionResult GetAll()
    {
        var users = userServices.GetAll();
        return Ok(users);
    }

    [HttpDelete("users/Delete")]
    public IActionResult Delete(Guid id)
    {
        userServices.Delete(id);
        return Ok();
    }

    //[HttpGet("users/{userId:guid}/wishlist")]
    public IActionResult GetWishlist(Guid userId)
    {
        var wishlist = userServices.GetWishlist(userId);
        if (wishlist == null)
            return NotFound("User not found.");
        return Ok(wishlist);
    }

    //[HttpPost("users/{userId:guid}/wishlist/{productId:guid}")]
    public IActionResult AddToWishlist(Guid userId, Guid productId)
    {
        var result = userServices.AddToWishlist(userId, productId);
        if (!result)
            return NotFound("User or product not found.");
        return Ok("Product added to wishlist.");
    }

    //[HttpDelete("users/{userId:guid}/wishlist/{productId:guid}")]
    public IActionResult RemoveFromWishlist(Guid userId, Guid productId)
    {
        var result = userServices.RemoveFromWishlist(userId, productId);
        if (!result)
            return NotFound("User or wishlist item not found.");
        return Ok("Product removed from wishlist.");
    }
}
