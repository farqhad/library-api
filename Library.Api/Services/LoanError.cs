namespace Library.Api.Services;

public enum LoanError
{
    None,
    BookNotFound,
    ReaderNotFound,
    BookAlreadyOnLoan,
    LoanNotFound,
    AlreadyReturned
}