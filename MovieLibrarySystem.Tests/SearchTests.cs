using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieLibrarySystem.Models;
using MovieLibrarySystem.Services;
using Xunit;

// SearchTests.cs
// Tests for Linear Search and Binary Search




namespace MovieLibrarySystem.Tests
{
    public class SearchTests
    {
        // Helper - creates a service with 3 movies already added
        private MovieService CreateServiceWithMovies()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "The Shawshank Redemption", "Frank Darabont", "Drama", 1994));
            service.AddMovie(new Movie("M2", "Jurassic Park", "Steven Spielberg", "Sci-Fi", 1993));
            service.AddMovie(new Movie("M3", "The Godfather", "Coppola", "Crime", 1972));
            return service;
        }

        // TEST 1 - Exact title match should find the movie
        [Fact]
        public void LinearSearch_ExactTitle_ReturnsCorrectMovie()
        {
            MovieService service = CreateServiceWithMovies();
            List<Movie> results = service.LinearSearchByTitle("Jurassic Park");
            Assert.Single(results);
            Assert.Equal("M2", results[0].MovieID);
        }

        // TEST 2 - Partial title should still find the movie
        [Fact]
        public void LinearSearch_PartialTitle_ReturnsMatch()
        {
            MovieService service = CreateServiceWithMovies();
            List<Movie> results = service.LinearSearchByTitle("jurassic");
            Assert.Single(results);
            Assert.Equal("Jurassic Park", results[0].Title);
        }

        // TEST 3 - Search should not care about capitals
        [Fact]
        public void LinearSearch_CaseInsensitive_StillFindsMovie()
        {
            MovieService service = CreateServiceWithMovies();
            List<Movie> results = service.LinearSearchByTitle("JURASSIC PARK");
            Assert.Single(results);
            Assert.Equal("Jurassic Park", results[0].Title);
        }

        // TEST 4 - Searching for something that does not exist returns empty list
        [Fact]
        public void LinearSearch_NoMatch_ReturnsEmptyList()
        {
            MovieService service = CreateServiceWithMovies();
            List<Movie> results = service.LinearSearchByTitle("Avengers");
            Assert.NotNull(results);
            Assert.Empty(results);
        }

        // TEST 5 - Searching on empty collection returns empty list
        [Fact]
        public void LinearSearch_EmptyCollection_ReturnsEmptyList()
        {
            MovieService service = new MovieService();
            List<Movie> results = service.LinearSearchByTitle("Jurassic Park");
            Assert.Empty(results);
        }

        // TEST 6 - Binary search finds movie by exact ID
        [Fact]
        public void BinarySearch_ExistingID_ReturnsCorrectMovie()
        {
            MovieService service = CreateServiceWithMovies();
            Movie result = service.BinarySearchByID("M2");
            Assert.NotNull(result);
            Assert.Equal("Jurassic Park", result.Title);
        }

        // TEST 7 - Binary search returns null when ID does not exist
        [Fact]
        public void BinarySearch_NonExistentID_ReturnsNull()
        {
            MovieService service = CreateServiceWithMovies();
            Movie result = service.BinarySearchByID("M999");
            Assert.Null(result);
        }

        // TEST 8 - FindByID using hashtable works correctly
        [Fact]
        public void FindByID_ExistingID_ReturnsCorrectMovie()
        {
            MovieService service = CreateServiceWithMovies();
            Movie result = service.FindByID("M3");
            Assert.NotNull(result);
            Assert.Equal("The Godfather", result.Title);
        }

        // TEST 9 - FindByID returns null for missing ID
        [Fact]
        public void FindByID_MissingID_ReturnsNull()
        {
            MovieService service = CreateServiceWithMovies();
            Movie result = service.FindByID("M999");
            Assert.Null(result);
        }
    }
}