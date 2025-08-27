// UserProfile.cs
using API.DTOs;
using AutoMapper;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>(); // Map จาก Entity -> DTO
    }
}