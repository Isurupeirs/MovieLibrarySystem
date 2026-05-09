using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieLibrarySystem.Models;
using MovieLibrarySystem.Services;
using Xunit;

// MovieManagementTests.cs
// Tests for adding and removing movies



namespace MovieLibrarySystem.Tests
{
    public class MovieManagementTests
    {
        private MovieService CreateService()
        {
            return new MovieService();
        }

        private Movie SampleMovie(string id = "M1", string title = "Fast and Furious 7")
        {
            return new Movie(id, title, "Director", "Action", 2010);
        }

        // TEST 1 - Adding a valid movie should store it correctly
        [Fact]
        public void AddMovie_ValidMovie_IsStoredAndRetrievable()
        {
            MovieService service = CreateService();
            Movie movie = SampleMovie();
            service.AddMovie(movie);
            List<Movie> all = service.GetAllMovies();
            Assert.Single(all);
            Assert.Equal("M1", all[0].MovieID);
            Assert.Equal("Fast and Furious 7", all[0].Title);
        }

        // TEST 2 - Duplicate ID should throw an error
        [Fact]
        public void AddMovie_DuplicateID_ThrowsInvalidOperationException()
        {
            MovieService service = CreateService();
            service.AddMovie(SampleMovie("M1", "Fast and Furious 7"));
            Assert.Throws<InvalidOperationException>(() =>
                service.AddMovie(SampleMovie("M1", "Interstellar")));
        }

        // TEST 3 - Adding multiple movies should store all of them
        [Fact]
        public void AddMovie_MultipleMovies_AllStored()
        {
            MovieService service = CreateService();
            service.AddMovie(SampleMovie("M1", "Fast and Furious 7"));
            service.AddMovie(SampleMovie("M2", "Jurassic World"));
            service.AddMovie(SampleMovie("M3", "Interstellar"));
            Assert.Equal(3, service.GetAllMovies().Count);
        }

        // TEST 4 - New movie should always start as Available
        [Fact]
        public void AddMovie_NewMovie_DefaultsToAvailable()
        {
            MovieService service = CreateService();
            service.AddMovie(SampleMovie());
            Movie movie = service.FindByID("M1");
            Assert.NotNull(movie);
            Assert.True(movie.IsAvailable);
            Assert.Equal("Available", movie.AvailabilityStatus);
        }

        // TEST 5 - Removing an existing movie should work
        [Fact]
        public void RemoveMovie_ExistingID_RemovesSuccessfully()
        {
            MovieService service = CreateService();
            service.AddMovie(SampleMovie("M1"));
            bool result = service.RemoveMovie("M1");
            Assert.True(result);
            Assert.Empty(service.GetAllMovies());
        }

        // TEST 6 - Removing a movie that does not exist returns false
        [Fact]
        public void RemoveMovie_NonExistentID_ReturnsFalse()
        {
            MovieService service = CreateService();
            service.AddMovie(SampleMovie("M1"));
            bool result = service.RemoveMovie("M999");
            Assert.False(result);
            Assert.Single(service.GetAllMovies());
        }

        // TEST 7 - Empty collection returns empty list not null
        [Fact]
        public void GetAllMovies_EmptyCollection_ReturnsEmptyList()
        {
            MovieService service = CreateService();
            List<Movie> result = service.GetAllMovies();
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}