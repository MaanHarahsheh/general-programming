/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package javaapplication4;

/**
 *
 * @author mhmaa
 */
public class JavaApplication4 {

    public static void main(String[] args) {
//        C c=new C();
//        c.m1(5d);
        int x =5;
        m1(x);
    }
     public static void m1(double x){
        System.out.println("Double m1()");
    }
    public static void m1(int x){
        System.out.println("int m1()");
    }
}
   
//class A{ 
//    public void m1(double x){
//        System.out.println("Double A.m1()");
//    }
//    public void m1(int x){
//        System.out.println("int A.m1()");
//    }
//}
//class B extends A{ 
//    public void m1(long x){
//        System.out.println("B.m1()");
//    }
//}
//class C extends B{ 
//    
//    public void m1(int x){
//        System.out.println("int C.m1()");
//    }
//    public void m1(long x){
//        System.out.println("long C.m1()");
//    }
//}