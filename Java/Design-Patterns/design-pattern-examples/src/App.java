public class App {
    public interface cpu {
        String display();
    }
    public class StanderdCpu implements cpu {
        @Override
        public String display() {
            return "Standard CPU";
        }
    }
    public class AdvancedCpu implements cpu{
        @Override
        public String display(){
            return "Advanced CPU";

        }
    }
    public interface motherboard {
        String display();
    }
    public class StandardMotherboard implements motherboard {
        @Override
        public String display() {
            return "Standard Motherboard";
        }
    }
    public class AdvancedMotherboard implements motherboard {
        @Override
        public String display() {
            return "Advanced Motherboard";
        }
    }
    public interface ComputerFactory {
        cpu createCpu();
        motherboard createMotherboard();
    }
    public class StandardComputerFactory implements ComputerFactory {
        @Override
        public cpu createCpu(){
            return new StanderdCpu();
        }
        @Override
        public motherboard createMotherboard() {
            return new StandardMotherboard();
        }
    }
    public class AdvancedComputerFactory implements ComputerFactory {
        @Override
        public cpu createCpu() {
            return new AdvancedCpu();
        }
        @Override
        public motherboard createMotherboard() {
            return new AdvancedMotherboard();
        }
    }
    public class Computer {
        cpu cpu;
        motherboard motherboard;
        public Computer(ComputerFactory factory) {
            this.cpu=factory.createCpu();
            this.motherboard=factory.createMotherboard();
        }
        public void display() {
            System.out.println("CPU: " + cpu.display());
            System.out.println("Motherboard: " + motherboard.display());
        }
    }
    public static void main(String[] args) throws Exception {
        System.out.println("Hello, World!");
        // abstract factory test
        // App app = new App();
        // Computer standardFactory = new App().new Computer(new App().new StandardComputerFactory());
        // standardFactory.display();
        // Computer advancedFactory = new App().new Computer(new App().new AdvancedComputerFactory());
        // advancedFactory.display();

        // builder test
        // Person person = new PersonBuilder().setName("John").setAge(30).build();
        Person p = new Person.Builder().setName("Jane").setAge(25).build();
    }
}
