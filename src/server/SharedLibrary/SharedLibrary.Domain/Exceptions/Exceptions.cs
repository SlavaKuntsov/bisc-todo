namespace Domain.Exceptions;

public class AlreadyExistsException(string msg) : Exception(msg) { }

public class BadRequestException(string msg) : Exception(msg) { }

public class NotFoundException(string msg) : Exception(msg) { }

public class InvalidTokenException(string msg) : Exception(msg) { }

public class UnprocessaleContentException(string msg) : Exception(msg) { }