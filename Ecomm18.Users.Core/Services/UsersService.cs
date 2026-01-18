using AutoMapper;
using Ecomm18.Users.Core.Dto;
using Ecomm18.Users.Core.Entities;
using Ecomm18.Users.Core.RepositoryContracts;
using Ecomm18.Users.Core.ServiceContracts;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm18.Users.Core.Services;
public class UsersService : IUsersService
{
    private readonly IRepository<ApplicationUser> _usersRepositoy;
    private readonly IUsersFilterRepository _usersFilterRepository;
    private readonly IAuthRepository _authRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<AddUserReq> _addUserReqValidator;
    private readonly IValidator<UpdateUserReq> _updateUserReqValidator;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

    public UsersService(IRepository<ApplicationUser> usersRepositoy,
                        IUsersFilterRepository usersFilterRepository,
                        IAuthRepository authRepository,
                        IMapper mapper,
                        IValidator<AddUserReq> addUserReqValidator,
                        IValidator<UpdateUserReq> updateUserReqValidator,
                        IPasswordHasher<ApplicationUser> passwordHasher)
    {
        _usersRepositoy = usersRepositoy;
        _usersFilterRepository = usersFilterRepository;
        _authRepository = authRepository;
        _mapper = mapper;
        _addUserReqValidator = addUserReqValidator;
        _updateUserReqValidator = updateUserReqValidator;
        _passwordHasher = passwordHasher;
    }
    public async Task<UserResponse> AddAsync(AddUserReq addUserReq)
    {
        await ValidateRequest(_addUserReqValidator, addUserReq);

        var user = _mapper.Map<ApplicationUser>(addUserReq);
        user.UserId = Guid.NewGuid();
        user.PasswordHash = _passwordHasher.HashPassword(user, addUserReq.Password!);
        await _usersRepositoy.AddAsync(user);

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<bool> DeleteAsync(Guid userId)
    {
        return await _usersRepositoy.DeleteAsync(userId);
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var usersList = await _usersRepositoy.GetAllAsync();
        return _mapper.Map<IEnumerable<UserResponse>>(usersList);
    }

    public async Task<IEnumerable<UserResponse>> GetAllByConditionAsync(UserFilters userFilters)
    {
        var usersList = await _usersFilterRepository.GetAllByConditionAsync(userFilters);
        return _mapper.Map<IEnumerable<UserResponse>>(usersList);
    }

    public async Task<UserResponse> GetByIdAsync(Guid userId)
    {
        var user = await _usersRepositoy.GetByIdAsync(userId);
        return _mapper.Map<UserResponse>(user);
    }

    public async Task<AuthenticationResponse> LoginAsync(string email, string password)
    {
        var user = await _authRepository.LoginAsync(email);

        if (user is null)
            throw new InvalidDataException("Invalid user credentials");

        var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, password);

        if (passwordVerificationResult == PasswordVerificationResult.Failed)
            throw new InvalidDataException("Invalid user credentials");

        var response = _mapper.Map<AuthenticationResponse>(user) with
        {
            Token = "Rashid Token",
            Success = true
        };


        return response;

    }

    public async Task<AuthenticationResponse> RegisterAsync(AddUserReq addUserReq)
    {
        await ValidateRequest(_addUserReqValidator, addUserReq);

        var user = _mapper.Map<ApplicationUser>(addUserReq);
        user.UserId = Guid.NewGuid();
        user.PasswordHash = _passwordHasher.HashPassword(user, addUserReq.Password!);
        var registeredUser = await _usersRepositoy.AddAsync(user);

        return _mapper.Map<AuthenticationResponse>(user) with
        {
            Token = "Rashid Token",
            Success = true
        };
    }

    public async Task<UserResponse> UpdateAsync(UpdateUserReq updateUserReq)
    {
        await ValidateRequest(_updateUserReqValidator, updateUserReq);

        var existingUser = await _usersRepositoy.GetByIdAsync(updateUserReq.UserId);

        if (existingUser is null)
            throw new InvalidDataException("No such user");


        var user = _mapper.Map<ApplicationUser>(updateUserReq);

        user.PasswordHash = _passwordHasher.HashPassword(existingUser, updateUserReq.Password!);

        await _usersRepositoy.UpdateAsync(user);

        return _mapper.Map<UserResponse>(user);
    }


    /// <summary>
    /// Validater request
    /// </summary>
    /// <typeparam name="TValidator"></AddUserRequestValidator></typeparam>
    /// <typeparam name="TRequest"></typeparam>
    /// <param name="validator">it will be IValidator<AddUserRequestValidator> etc</param>
    /// <param name="request">It will be AddUserRequest or UpdateUserRequsest</param>
    /// <returns></returns>
    /// <exception cref="InvalidDataException"></exception>
    private async Task ValidateRequest<TValidator, TRequest>(TValidator validator, TRequest request) where TValidator : IValidator<TRequest>
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
        {
            string errors = string.Join(",", validation.Errors.Select(e => e.ErrorMessage));

            throw new InvalidDataException(errors);
        }
    }
}
