using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieLibrarySystem.Models;
using MovieLibrarySystem.Services;
using Xunit;

// SortTests.cs
// Tests for Bubble Sort and Merge Sort



namespace MovieLibrarySystem.Tests
{
    public class SortTests
    {
        // Helper - creates unsorted movies
        private MovieService CreateUnsortedService()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M3", "The Matrix", "Wachowski", "Action", 1999));
            service.AddMovie(new Movie("M1", "Interstellar", "Nolan", "Sci-Fi", 2014));
            service.AddMovie(new Movie("M2", "Inception", "Nolan", "Sci-Fi", 2010));
            return service;
        }

        // TEST 1 - Bubble sort should order titles A to Z
        [Fact]
        public void BubbleSort_MultipleMovies_SortedAlphabeticallyByTitle()
        {
            MovieService service = CreateUnsortedService();
            List<Movie> sorted = service.BubbleSortByTitle();
            Assert.Equal("Inception", sorted[0].Title);
            Assert.Equal("Interstellar", sorted[1].Title);
            Assert.Equal("The Matrix", sorted[2].Title);
        }

        // TEST 2 - Bubble sort with one movie returns same movie
        [Fact]
        public void BubbleSort_SingleMovie_ReturnsSameMovie()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "Inception", "Nolan", "Sci-Fi", 2010));
            List<Movie> sorted = service.BubbleSortByTitle();
            Assert.Single(sorted);
            Assert.Equal("Inception", sorted[0].Title);
        }

        // TEST 3 - Bubble sort on already sorted list stays in order
        [Fact]
        public void BubbleSort_AlreadySorted_RemainsInOrder()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "Alien", "Scott", "Sci-Fi", 1979));
            service.AddMovie(new Movie("M2", "Batman", "Nolan", "Action", 2005));
            service.AddMovie(new Movie("M3", "Casanova", "Hallam", "Drama", 2005));
            List<Movie> sorted = service.BubbleSortByTitle();
            Assert.Equal("Alien", sorted[0].Title);
            Assert.Equal("Batman", sorted[1].Title);
            Assert.Equal("Casanova", sorted[2].Title);
        }

        // TEST 4 - Merge sort should order by year oldest to newest
        [Fact]
        public void MergeSort_MultipleMovies_SortedByYearAscending()
        {
            MovieService service = CreateUnsortedService();
            List<Movie> sorted = service.MergeSortByYear();
            Assert.Equal(1999, sorted[0].ReleaseYear);
            Assert.Equal(2010, sorted[1].ReleaseYear);
            Assert.Equal(2014, sorted[2].ReleaseYear);
        }

        // TEST 5 - Merge sort with one movie returns same movie
        [Fact]
        public void MergeSort_SingleMovie_ReturnsSameMovie()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "Inception", "Nolan", "Sci-Fi", 2010));
            List<Movie> sorted = service.MergeSortByYear();
            Assert.Single(sorted);
            Assert.Equal(2010, sorted[0].ReleaseYear);
        }

        // TEST 6 - Merge sort with same year keeps all movies
        [Fact]
        public void MergeSort_DuplicateYears_AllMoviesKept()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "Inception", "Nolan", "Sci-Fi", 2010));
            service.AddMovie(new Movie("M2", "Toy Story 3", "Unkrich", "Family", 2010));
            service.AddMovie(new Movie("M3", "Black Swan", "Aronof", "Drama", 2010));
            List<Movie> sorted = service.MergeSortByYear();
            Assert.Equal(3, sorted.Count);
            Assert.All(sorted, m => Assert.Equal(2010, m.ReleaseYear));
        }
    }
}