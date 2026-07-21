using GymManagementSystem.BLL.services.Interfaces;
using GymManagementSystem.BLL.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionService(  IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct);
            if (!sessions.Any())
                return [];
            var sessionViewModel = sessions.OrderByDescending(S => S.StartDate)
                .Select(S => new SessionViewModel()
                {
                    Id = S.Id,
                    Description = S.Description,
                    TrainerName = S.Trainer.Name,
                    CategoryName = S.Category.CategoryName,
                    StartDate = S.StartDate,
                    EndDate = S.EndDate,
                    Capacity = S.capacity,


                });
            foreach(var session in sessionViewModel) 
            {
                session.AvailableSlots = session.Capacity - await  _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id ,ct);
            }
            return sessionViewModel;    



        }
    }
}
