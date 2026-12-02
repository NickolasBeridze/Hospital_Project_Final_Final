using Hospital_Project.Models;

namespace Hospital_Project.Interfaces
{
    // Admin and doctors are created in code; only their balances and passwords are stored.
    public interface IStaffRepository
    {
        Task LoadBalancesAsync(List<Doctor> doctors);

        Task SaveBalancesAsync(List<Doctor> doctors);

        Task LoadPasswordsAsync(Admin admin, List<Doctor> doctors);

        Task SavePasswordsAsync(Admin admin, List<Doctor> doctors);
    }
}
