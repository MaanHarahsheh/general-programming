/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package javaapplication1;

/**
 *
 * @author mhmaa
 */
public class genericStack<T> {
    private final java.util.ArrayDeque<T> elements = new java.util.ArrayDeque<>();

    public void push(T value) {
        elements.push(value);
    }

    public T pop() {
        return elements.pop();
    }

    public boolean isEmpty() {
        return elements.isEmpty();
    }

    public genericStack() {
    }
    
    
}
