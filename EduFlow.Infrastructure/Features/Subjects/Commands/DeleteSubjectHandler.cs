using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Application.Interfaces.UnitOfWork;
using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Commands
{
    public class DeleteSubjectHandler : IRequestHandler<DeleteSubjectCommand, string>
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSubjectHandler(ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
        {
            _subjectRepository = subjectRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
        {
            var subject = await _subjectRepository.GetByIdAsync(request.Id);

            if (subject == null)
                return "Subject not found";

            // 🔥 Soft Delete
            subject.IsDeleted = true;

            await _unitOfWork.SaveChangesAsync();

            return "Subject deleted successfully";
        }
    }
}