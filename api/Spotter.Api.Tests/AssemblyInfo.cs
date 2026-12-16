using Xunit;

// Tests share a real database, so run them serially to keep migrations from racing.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
