package util;

public class LinkedListStack<E> implements Stack<E> {
    // Nested class for the Node
    private class Node {
        E value;           // Renamed from 'data'
        Node nextNode; // Renamed from 'next'

        public Node(E value) {
            this.value = value;
            this.nextNode = null;
        }
    }

    private Node headNode;  // Renamed 'top' to 'headNode'

    public LinkedListStack() {
        this.headNode = null;
    }

    @Override
    public void push(E element) {
        Node newNode = new Node(element); // Renamed 'e' to 'element'
        newNode.nextNode = headNode;
        headNode = newNode;
    }

    @Override
    public E pop() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }
        E value = peek();
        headNode = headNode.nextNode;
        return value;
    }

    @Override
    public E peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }
        return headNode.value;
    }

    @Override
    public boolean isEmpty() {
        return headNode == null;
    }
}

