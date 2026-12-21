/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package test;

/**
 *
 * @author mhmaa
 */
public class Test { 
  public static void main(String[] args) {
    B b = new B();
    b.m("man");
    System.out.println("i is " + b.i);
  }
}

class A {
  int i;

  public void m(int i) {
      this.i=i;
      System.out.println("m.A");;
  }
}

class B extends A {
  public void m(String s) {
        this.i=400;
      System.out.println("m.B");
  }
}
