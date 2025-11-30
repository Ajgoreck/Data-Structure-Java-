package util;

public class LinkedListQueue<E> implements Queue<E> {
    // Inner class for defining each node in the queue
    private static class Node<E> {
        E value;        // Renamed 'data' to 'value'
        Node<E> nextNode;  // Renamed 'next' to 'nextNode'

        public Node(E value) {
            this.value = value;
            this.nextNode = null;
        }
    }

    private Node<E> head;  // Renamed 'front' to 'head'
    private Node<E> tail;  // Renamed 'rear' to 'tail'
    private int elementCount;   // Renamed 'size' to 'elementCount'

    public LinkedListQueue() {
        this.head = null;
        this.tail = null;
        this.elementCount = 0;
    }

    @Override
    public void enqueue(E element) {
        Node<E> newNode = new Node<>(element);  // Renamed 'data' to 'element'
        if (isEmpty()) {
            head = newNode;
        } else {
            tail.nextNode = newNode;
        }
        tail = newNode;
        elementCount++;
    }

    @Override
    public E dequeue() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }
        E frontElement = head.value;
        head = head.nextNode;
        elementCount--;
        if (isEmpty()) {
            tail = null;  // Reset tail when queue is empty
        }
        return frontElement;
    }

    @Override
    public E peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }
        return head.value;  // Return the element at the front of the queue
    }

    @Override
    public boolean isEmpty() {
        return head == null;
    }

    public int size() {
        return elementCount;  // Return the current size of the queue
    }
}

