using MediatR;
using Microsoft.AspNetCore.Identity;

namespace StackOverflowLite.Application.Users;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, bool>
{
    // UserManager হলো ASP.NET Identity-এর নিজস্ব টুল, যেটা ইউজার তৈরি করতে সাহায্য করে
    private readonly UserManager<IdentityUser> _userManager;

    public RegisterUserCommandHandler(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // ১. নতুন ইউজার অবজেক্ট তৈরি করা
        var user = new IdentityUser
        {
            UserName = request.Username,
            Email = request.Email
        };

        // ২. পাসওয়ার্ড দিয়ে ইউজার সেভ করার চেষ্টা করা
        var result = await _userManager.CreateAsync(user, request.Password);

        // ৩. কাজ সাকসেসফুল হলে true রিটার্ন করবে, নাহলে false
        return result.Succeeded;
    }
}