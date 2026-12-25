namespace CinemaMvc.ViewModels;

public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);
public record GenreCountVm(string GenreName, int Count);
public record MovieRentCountVm(string Title, int Count);
public record RentalHistoryVm(string MovieTitle, DateTime RentedAt);