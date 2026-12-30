using AutoMapper;
using EduFlow.Application.Interfaces.UnitOfWork;
using EduFlow.Domain.Entities;
using MediatR;

namespace EduFlow.Infrastructure.Features.Auth.Queries
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            // ✅ جيب اليوزر
            var user = await _unitOfWork.Auths.GetUserByIdAsync(request.UserId);

            // ❌ لو مش موجود
            if (user == null)
                throw new Exception($"User with Id {request.UserId} not found");

            // ✅ ماب للـ DTO
            var userDto = _mapper.Map<UserDto>(user);

            return userDto;
        }
    }
}