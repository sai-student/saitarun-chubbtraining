
import { Component, inject, signal } from '@angular/core';
import { PostService, Post } from '../post-service';

@Component({
  selector: 'app-post-management',
  imports: [],
  templateUrl: './post-management.html',
  styleUrl: './post-management.css'
})
export class PostManagement {

  postService = inject(PostService);

  posts = signal<Post[]>([]);

  message = signal('');

  selectedPost = signal<Post | null>(null);


  loadPosts() {

    this.postService.getPosts().subscribe({

      next: data => {
        this.posts.set(data);
        this.message.set('Posts loaded successfully');
      },

      error: err => {
        console.log(err);
        this.message.set('Unable to load posts');
      }

    });

  }


  getPost(id: number) {

    this.selectedPost.set(null);

    this.postService.getPostById(id).subscribe({

      next: data => {
        console.log(data);
        this.selectedPost.set(data);
        this.message.set('Post found: ' + data.title);
      },

      error: err => {
        console.log(err);

        if (err.status === 404) {
          this.message.set('Invalid Post ID. Post not found');
        } else {
          this.message.set('Post could not be retrieved');
        }
      }

    });

  }


  addPost() {

    let newPost = {
      userId: 1,
      title: 'Angular Services',
      body: 'Learning Angular HttpClient, Observables and Signals'
    };

    this.postService.addPost(newPost).subscribe({

      next: data => {

        console.log('Created:', data);

        this.posts.update(oldPosts => [
          ...oldPosts.filter(p => p.id !== data.id),
          data
        ]);

        this.message.set('Post created successfully');

      },

      error: err => {
        console.log(err);
        this.message.set('Unable to create post');
      }

    });

  }


  updatePost(post: Post) {

    let updatedPost = {
      ...post,
      title: 'Updated Post',
      body: 'This post has been updated successfully'
    };

    this.postService.updatePost(
      post.id, updatedPost
    ).subscribe({

      next: data => {

        console.log('Updated:', data);

        this.posts.update(oldPosts =>
          oldPosts.map(p => p.id === post.id ? data : p)
        );

        if (this.selectedPost()?.id === post.id) {
          this.selectedPost.set(data);
        }

        this.message.set('Post updated successfully');

      },

      error: err => {
        console.log(err);
        this.message.set('Unable to update post');
      }

    });

  }


  deletePost(id: number) {

    this.postService.deletePost(id).subscribe({

      next: data => {

        console.log('Deleted:', data);

        this.posts.update(oldPosts =>
          oldPosts.filter(p => p.id !== id)
        );

        if (this.selectedPost()?.id === id) {
          this.selectedPost.set(null);
        }

        this.message.set('Post deleted successfully');

      },

      error: err => {
        console.log(err);
        this.message.set('Unable to delete post');
      }

    });

  }

}
