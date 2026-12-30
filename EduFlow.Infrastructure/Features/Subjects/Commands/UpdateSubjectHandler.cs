using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Commands
{
    public class UpdateSubjectHandler : IRequestHandler<UpdateSubjectCommand, string>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSubjectHandler(ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
        {
            _subjectRepository = subjectRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
        {
            var subject = await _subjectRepository.GetByIdAsync(request.Id);

            if (subject == null || subject.IsDeleted)
                return "Subject not found";

            subject.Name = request.Name;
            subject.Description = request.Description;

            await _unitOfWork.SaveChangesAsync();

            return "Subject updated successfully";
        }
    }
}