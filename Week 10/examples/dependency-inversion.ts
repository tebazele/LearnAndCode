// Bad Example of Dependency Inversion

/* Here, the Logger class directly depends on the concrete implementation ConsoleLogger
   if you want to change the logging mechanism in the future, you'd have to modify the MessageLogger class, which violates the Open/Closed Principle (another SOLID principle)
*/
class ConsoleLogger {
    log(message: string): void {
        console.log(message);
    }
}

class MessageLogger {
    private logger: ConsoleLogger;

    constructor(logger: ConsoleLogger) {
        this.logger = logger;
    }

    logMessage(message: string): void {
        this.logger.log(message);
    }
}

// We'll define an interface for logging, and the MessageLogger class will depend on this abstraction rather than a concrete implementation.
interface ILogger {
    log(message: string): void;
}

// Console logger implementation
class ConsoleLogger1 implements ILogger {
    log(message: string): void {
        console.log(message);
    }
}

// API logger implementation
class ApiLogger implements ILogger {
    log(message: string): void {
        // Simulating an API call
        console.log(`Sending '${message}' to an API endpoint...`);
    }
}

class KafkaLogger implements ILogger {
    log(message: string): void {
        // Simulating a Kafka call
        console.log(`Sending '${message}' to a Kafka topic...`);
    }
}

class MessageLogger1 {
    private logger: ILogger;

    constructor(logger: ILogger) {
        this.logger = logger;
    }

    logMessage(message: string): void {
        this.logger.log(message);
    }
}

// Now, when creating an instance of MessageLogger, you can decide which logging mechanism to use
const consoleLogger = new MessageLogger(new ConsoleLogger());
consoleLogger.logMessage("This logs to the console!");

const apiLogger = new MessageLogger(new ApiLogger());
apiLogger.logMessage("This sends the message to an API!");