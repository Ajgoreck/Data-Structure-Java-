package util;

public class ArrayQueue<E> implements Queue<E> {
    private E[] queueArray;  // Renamed 'elements' to 'queueArray'
    private int startIndex;  // Renamed 'front' to 'startIndex'
    private int endIndex;    // Renamed 'rear' to 'endIndex'
    private int queueSize;   // Renamed 'size' to 'queueSize'
    private static final int INITIAL_CAPACITY = 10;  // Changed constant name

    @SuppressWarnings("unchecked")
    public ArrayQueue() {
        this.queueArray = (E[]) new Object[INITIAL_CAPACITY];
        this.startIndex = 0;
        this.endIndex = 0;
        this.queueSize = 0;
    }

    @Override
    public void enqueue(E element) {
        if (queueSize == queueArray.length) {
            expandCapacity();  // Renamed 'resize' to 'expandCapacity'
        }
        queueArray[endIndex] = element;
        endIndex = (endIndex + 1) % queueArray.length;  // Wrap around circular queue
        queueSize++;
    }

    @Override
    public E dequeue() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }
        E frontElement = queueArray[startIndex];
        queueArray[startIndex] = null;  // Clear reference for garbage collection
        startIndex = (startIndex + 1) % queueArray.length;  // Wrap around circular queue
        queueSize--;
        return frontElement;
    }

    @Override
    public E peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }
        return queueArray[startIndex];
    }

    @Override
    public boolean isEmpty() {
        return queueSize == 0;
    }

    public int size() {
        return queueSize;
    }

    @SuppressWarnings("unchecked")
    private void expandCapacity() {
        int newCapacity = queueArray.length * 2;
        E[] newQueueArray = (E[]) new Object[newCapacity];
        for (int i = 0; i < queueSize; i++) {
            newQueueArray[i] = queueArray[(startIndex + i) % queueArray.length];  // Copy elements in order
        }
        queueArray = newQueueArray;
        startIndex = 0;
        endIndex = queueSize;
    }
}
