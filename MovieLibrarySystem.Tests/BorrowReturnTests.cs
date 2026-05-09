using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieLibrarySystem.Models;
using MovieLibrarySystem.Services;
using Xunit;

// BorrowReturnTests.cs
// Tests for Borrow, Return and Queue




namespace MovieLibrarySystem.Tests
{
    public class BorrowReturnTests
    {
        // Helper - creates a service with one movie ready to borrow
        private MovieService CreateServiceWithOneMovie()
        {
            MovieService service = new MovieService();
            service.AddMovie(new Movie("M1", "Inception", "Nolan", "Sci-Fi", 2010));
            return service;
        }

        // TEST 1 - Borrowing an available movie returns success message
        [Fact]
        public void BorrowMovie_AvailableMovie_ReturnsSuccessMessage()
        {
            MovieService service = CreateServiceWithOneMovie();
            string result = service.BorrowMovie("M1", "Alice");
            Assert.Contains("borrowed", result, StringComparison.OrdinalIgnoreCase);
        }

        // TEST 2 - Borrowing marks the movie as not available
        [Fact]
        public void BorrowMovie_AvailableMovie_MarksAsBorrowed()
        {
            MovieService service = CreateServiceWithOneMovie();
            service.BorrowMovie("M1", "Alice");
            Movie movie = service.FindByID("M1");
            Assert.False(movie.IsAvailable);
            Assert.Equal("Borrowed", movie.AvailabilityStatus);
        }

        // TEST 3 - Borrowing unavailable movie adds user to queue
        [Fact]
        public void BorrowMovie_UnavailableMovie_AddsToQueue()
        {
            MovieService service = CreateServiceWithOneMovie();
            service.BorrowMovie("M1", "Alice");
            string result = service.BorrowMovie("M1", "Bob");
            Assert.Contains("waiting", result, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(1, service.GetQueueCount("M1"));
        }

        // TEST 4 - Queue order is correct FIFO
        [Fact]
        public void BorrowMovie_MultipleUsersWaiting_QueueOrderIsCorrect()
        {
            MovieService service = CreateServiceWithOneMovie();
            service.BorrowMovie("M1", "Alice");
            service.BorrowMovie("M1", "Bob");
            service.BorrowMovie("M1", "Carol");
            List<string> queue = service.GetWaitingList("M1");
            Assert.Equal(2, queue.Count);
            Assert.Equal("Bob", queue[0]);
            Assert.Equal("Carol", queue[1]);
        }

        // TEST 5 - Empty username throws error
        [Fact]
        public void BorrowMovie_EmptyUsername_ThrowsArgumentException()
        {
            MovieService service = CreateServiceWithOneMovie();
            Assert.Throws<ArgumentException>(() =>
                service.BorrowMovie("M1", ""));
        }

        // TEST 6 - Returning a movie marks it as available
        [Fact]
        public void ReturnMovie_BorrowedMovie_MarksAsAvailable()
        {
            MovieService service = CreateServiceWithOneMovie();
            service.BorrowMovie("M1", "Alice");
            service.ReturnMovie("M1");
            Movie movie = service.FindByID("M1");
            Assert.True(movie.IsAvailable);
        }

        // TEST 7 - Returning auto assigns to next person in queue
        [Fact]
        public void ReturnMovie_WithQueue_AutoAssignsToNextUser()
        {
            MovieService service = CreateServiceWithOneMovie();
            service.BorrowMovie("M1", "Alice");
            service.BorrowMovie("M1", "Bob");
            string result = service.ReturnMovie("M1");
            Assert.Contains("Bob", result);
            Assert.False(service.FindByID("M1").IsAvailable);
            Assert.Equal(0, service.GetQueueCount("M1"));
        }

        // TEST 8 - Returning a movie not borrowed shows warning
        [Fact]
        public void ReturnMovie_NotBorrowed_ReturnsWarningMessage()
        {
            MovieService service = CreateServiceWithOneMovie();
            string result = service.ReturnMovie("M1");
            Assert.Contains("not borrowed", result, StringComparison.OrdinalIgnoreCase);
        }

        // TEST 9 - Nobody waiting returns zero queue count
        [Fact]
        public void GetQueueCount_NoWaiting_ReturnsZero()
        {
            MovieService service = CreateServiceWithOneMovie();
            Assert.Equal(0, service.GetQueueCount("M1"));
        }
    }
}
