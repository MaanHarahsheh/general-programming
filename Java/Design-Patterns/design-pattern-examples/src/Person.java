// public class Person {
//     private String name;
//     private int age;
//     private String address;

//     public Person(String name, int age, String address) {
//         this.name = name;
//         this.age = age;
//         this.address = address;
//     }
// }

// public class Person {
//     private String name;
//     private int age;
//     private String address;

//     public Person(Builder builder) {
//         this.name = builder.name;
//         this.age = builder.age;
//         this.address = builder.address;
//     }

//     public static class Builder {
//     private String name;
//     private int age;
//     private String address;

//     public Person build() {
//         return new Person(this);
//     }
    
//     public Builder setName(String name) {
//         this.name = name;
//         return this;
//     }
//     public Builder setAge(int age) {
//         this.age = age;
//         return this;
//     }
//     public Builder setAddress(String address) {
//         this.address = address;
//         return this;
//     }
// }
// }

public class Person {
    private Attributes attribute;

    static private class Attributes {
        private String name;
        private int age;
        private String address;

        
    }

    public Person(Attributes attribute) {
        this.attribute = attribute;
    }

    public static class Builder {
    private Attributes attribute = new Attributes();

    public Person build() {
        return new Person(this.attribute);
    }
    
    public Builder setName(String name) {
        this.attribute.name = name;
        return this;
    }
    public Builder setAge(int age) {
        this.attribute.age = age;
        return this;
    }
    public Builder setAddress(String address) {
        this.attribute.address = address;
        return this;
    }
}
}