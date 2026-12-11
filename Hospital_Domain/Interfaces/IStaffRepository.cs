using Hospital_Project.Models;

namespace Hospital_Project.Interfaces
{
    public interface IStaffRepository
    {
        Task LoadBalancesAsync(List<Doctor> doctors);

        Task SaveBalancesAsync(List<Doctor> doctors);

        Task LoadPasswordsAsync(Admin admin, List<Doctor> doctors);

        Task SavePasswordsAsync(Admin admin, List<Doctor> doctors);
        Task<List<Doctor>> LoadAddedDoctorsAsync();
        Task SaveAddedDoctorsAsync(List<Doctor> doctors);
    }
}
