import java.io.*;

public class Lab24_3 {

    public static void run() throws Exception {

        String path = "text.txt";

        FileWriter fw = new FileWriter(path);
        fw.write("Hello\n");
        fw.write("123\n");
        fw.write("3.14\n");
        fw.close();

        fw = new FileWriter(path, true);
        fw.write("Append line\n");
        fw.close();

        System.out.println("=== N SYMBOLS ===");
        FileReader fr = new FileReader(path);
        char[] buffer = new char[5];
        fr.read(buffer, 0, 5);
        System.out.println(new String(buffer));
        fr.close();

        System.out.println("=== FULL BUFFER ===");
        fr = new FileReader(path);
        char[] fullBuffer = new char[1000];
        int len = fr.read(fullBuffer);
        System.out.println(new String(fullBuffer, 0, len));
        fr.close();

        System.out.println("=== LINES ===");
        BufferedReader br = new BufferedReader(new FileReader(path));
        String line;

        while ((line = br.readLine()) != null) {
            System.out.println(line);
        }
        br.close();

        System.out.println("=== CHAR BY CHAR ===");
        fr = new FileReader(path);
        int ch;

        while ((ch = fr.read()) != -1) {
            System.out.print((char) ch);
        }

        fr.close();
    }
}
