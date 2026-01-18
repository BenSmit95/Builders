namespace Benjitek.Builders.Tests;

public class AddableExtensionsTests
{
    public class AddOptional_Struct
    {
        public class When_other_is_null
        {
            [Fact]
            public void Returns_subject_as_is()
            {
                // Arrange
                var subject = new AddableStructMock(10);

                // Act
                var result = subject.AddOptional(null);

                // Assert
                Assert.Same(subject, result);
            }
        }

        public class When_other_has_value
        {
            [Fact]
            public void Returns_result_of_Add_with_other_value()
            {
                // Arrange
                var subject = new AddableStructMock(10);
                int other = 5;

                // Act
                var result = subject.AddOptional(other);

                // Assert
                Assert.Equal(15, result.Value);
            }
        }
    }

    public class AddOptional_Class
    {
        public class When_other_is_null
        {
            [Fact]
            public void Returns_subject_as_is()
            {
                // Arrange
                var subject = new AddableClassMock(10);

                // Act
                var result = subject.AddOptional(null);

                // Assert
                Assert.Same(subject, result);
            }
        }

        public class When_other_is_not_null
        {
            [Fact]
            public void Returns_result_of_Add_with_other()
            {
                // Arrange
                var subject = new AddableClassMock(10);
                var other = new IntWrapper(5);
                // Act
                var result = subject.AddOptional(other);
                // Assert
                Assert.Equal(15, result.Value);
            }
        }
    }

    private class AddableStructMock(int value) : IAddable<AddableStructMock, int>
    {
        public int Value => value;

        public AddableStructMock Add(int other)
        {
            return new AddableStructMock(value + other);
        }
    }

    private class AddableClassMock(int value) : IAddable<AddableClassMock, IntWrapper>
    {
        public int Value => value;

        public AddableClassMock Add(IntWrapper other)
        {
            return new AddableClassMock(value + other.Value);
        }
    }

    private record IntWrapper(int Value);
}
