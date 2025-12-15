using Kollywood_Movie_App.Models;

namespace Kollywood_Movie_App.NewFolder
{
    public class MovieRepo
    {
        private readonly AppDbContext _context;
        public MovieRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Movie> GetMovie(int Id)
        {
            try
            {
                var response = _context.Movies.First(c => c.Id == Id);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
