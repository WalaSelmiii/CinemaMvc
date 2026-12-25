using CinemaMvc.Models;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public interface IRentalService
{
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<List<MovieRentCountVm>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
    Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);
}