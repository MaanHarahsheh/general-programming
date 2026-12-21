import java.util.*;

abstract class Component {
    public abstract void add(Component component);
    public abstract void remove(Component component);
    public abstract void display();
}
/*public*/ class Leaf extends Component {
    @Override
    public void add(Component component) {
        throw new UnsupportedOperationException("Leaf nodes cannot have children.");
    }

    @Override
    public void remove(Component component) {
        throw new UnsupportedOperationException("Leaf nodes cannot have children.");
    }

    @Override
    public void display() {
        System.out.println("Leaf node");
    }
}
public class Composite extends Component {
    private List<Component> children;

    public Composite() {
        this.children = new ArrayList<>();
    }

    @Override
    public void add(Component component) {
        children.add(component);
    }

    @Override
    public void remove(Component component) {
        children.remove(component);
    }

    @Override
    public void display() {
        for (Component child : children) {
            child.display();
        }
    }
}

