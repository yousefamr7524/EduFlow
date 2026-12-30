using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

namespace EduFlow.Infrastructure.Features.Rooms.Commands
{
    public class UpdateRoomHandler : IRequestHandler<UpdateRoomCommand, string>
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRoomHandler(IRoomRepository roomRepository, IUnitOfWork unitOfWork)
        {
            _roomRepository = roomRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            var room = await _roomRepository.GetByIdAsync(request.Id);

            if (room == null)
                return "Room not found";

            room.Name = request.Name;
            room.Capacity = request.Capacity;
            room.Location = request.Location;
            room.IsAvailable = request.IsAvailable;


            await _unitOfWork.SaveChangesAsync();

            return "Room updated successfully";
        }
    }
}