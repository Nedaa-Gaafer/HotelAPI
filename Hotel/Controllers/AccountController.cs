using Hotel.Applecation.Services;
using Hotel.DTOs.UserDtos;
using Hotel.Models;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly JwtService _jwtService;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, JwtService jwtService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto createUser)
        {
            if (ModelState.IsValid)
            {
                var user = createUser.Adapt<AppUser>();
                IdentityResult res = await _userManager.CreateAsync(user, createUser.Password);
                if (res.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return Ok("User Register Succesfully");
                }
                foreach (var item in res.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return BadRequest();

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto userDto)
        {

            if (ModelState.IsValid)
            {
                var foundUser = await _userManager.FindByNameAsync(userDto.UserName);
                if (foundUser != null)
                {
                    var found = await _userManager.CheckPasswordAsync(foundUser, userDto.Password);
                    if (found)
                    {
                        // await _signInManager.SignInAsync(foundUser, false);

                        //creatToken
                        var token = await  _jwtService.GenerateToken(foundUser);

                        return Ok(new {token});
                    }

                }
                ModelState.AddModelError("", "Invalid username or password");

            }

            return Unauthorized("invalid credentials");

        }

        [HttpGet]
        public IActionResult GetAllUser()
        {
            return Ok(_userManager.Users.ToList());
        }

    }
}
