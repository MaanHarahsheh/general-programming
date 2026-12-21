/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package javaapplication7;

/**
 *
 * @author mhmaa
 */
public class JavaApplication7 {

    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {
        try {
            throw new IllegalAccessException("5");
        } catch (Exception e) {
            System.out.println(e.getMessage());
        }finally{System.out.println("finally");
        }
    }
    
}
