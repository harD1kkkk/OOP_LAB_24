import java.io.*;

public class Lab24_2 {
    public static void run() throws Exception {
        String path = "data.bin";

        DataOutputStream dos = new DataOutputStream(new FileOutputStream(path));
        dos.writeInt(10);
        dos.writeDouble(2.5);
        dos.writeBoolean(true);
        dos.writeChars("Hello");
        dos.close();

        dos = new DataOutputStream(new FileOutputStream(path, true));
        dos.writeInt(999);
        dos.close();

        DataInputStream dis = new DataInputStream(new FileInputStream(path));

        System.out.println(dis.readInt());
        System.out.println(dis.readDouble());
        System.out.println(dis.readBoolean());

        for (int i = 0; i < 5; i++)
            System.out.print(dis.readChar());

        System.out.println();
        System.out.println(dis.readInt());

        dis.close();
    }
}
