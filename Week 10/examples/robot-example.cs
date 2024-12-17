public class Robot {
    private ICutter cutter;
    private IPoke poker;
    private IEater eater;


    public Robot(ICutter cutter, IPoke poker, IEater eater) {
        this.cutter = cutter;
        this.poker = poker;
        this.eater = eater;
    }

    public void EatSteak() {
        // Cut
        cutter.Cut();
        // Poke
        poker.Poke();
        // Eat
        eater.Eat();
    }
}


public interface ICutter {
    void Cut();
}

public class SteakKnife : ICutter {
    public void Cut() {
        // Cut
    }
}

public class ButterKnife : ICutter {
    public void Cut() {
        // Cut
    }
}

public interface IPoke {
    void Poke();
}

public class Fork : IPoke {
    public void Poke() {
        // Poke
    }
}

public class Spork : IPoke {
    public void Poke() {
        // Poke
    }
}

public class Chopsticks : IPoke {
    public void Poke() {
        // Poke
    }
}

public interface IEater {
    void Eat();
}

public class Human : IEater {
    public void Eat() {
        // Eat
    }
}

public class Dog : IEater {
    public void Eat() {
        // Eat
    }
}

public class Cat : IEater {
    public void Eat() {
        // Eat
    }
}



public class Program {
    public static void Main() {
        var robot = new Robot(new SteakKnife(), new Fork(), new Human());
        robot.EatSteak();

        var robot2 = new Robot(new ButterKnife(), new Spork(), new Dog());
        robot2.EatSteak();

        var robot3 = new Robot(new ButterKnife(), new Chopsticks(), new Cat());
        robot3.EatSteak();

    }
}