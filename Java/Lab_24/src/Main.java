import java.util.Scanner;

public class Main {

    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);

        while (true) {

            System.out.println("1 - Binary files");
            System.out.println("2 - Text files");
            System.out.println("0 - Exit");

            int choice = Integer.parseInt(sc.nextLine());

            switch (choice) {

                case 1:
                    try {
                        Lab24_2.run();
                    } catch (Exception e) {
                        System.out.println("Error: " + e.getMessage());
                    }
                    break;

                case 2:
                    try {
                        Lab24_3.run();
                    } catch (Exception e) {
                        System.out.println("Error: " + e.getMessage());
                    }
                    break;

                case 0:
                    System.out.println("Exit...");
                    return;

                default:
                    System.out.println("Wrong choice!");
            }
        }
    }
}
